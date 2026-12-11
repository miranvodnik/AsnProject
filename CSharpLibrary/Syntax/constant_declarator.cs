//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule constant-declarator
	//

	[DataContract]
	public class	constant_declarator : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule constant-declarator
		public enum production_kind : ushort	// enumerated production(s) of syntax rule constant-declarator
		{
			g_constant_declarator_1 = 1,	// identifier '=' constant-expression

		};
		#endregion
		#region production markers associated with the syntax rule constant-declarator

		// markers associated with production: constant-declarator -> identifier '=' constant-expression

		public enum production_marker_1 : ushort
		{
			m_identifier,
			m_constant_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule constant-declarator

		// Constructor declaration(s) associated with production(s) of syntax rule constant-declarator

		//
		// Constructor associated with the following production(s)
		// constant-declarator -> identifier '=' constant-expression

		//

		public constant_declarator (identifier p_identifier, SyntaxTreeToken p_token, constant_expression p_constant_expression) : base ((uint) ProductionID._constant_declarator_ID, (uint) production_kind.g_constant_declarator_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_identifier = p_identifier;
			children[1] = m_equ_op = p_token;
			children[2] = m_constant_expression = p_constant_expression;
		}

		public constant_declarator () { }

		// Copy constructor

		public constant_declarator (constant_declarator p_constant_declarator) : base (p_constant_declarator.id, p_constant_declarator.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_constant_declarator.appInfo;
			switch ((production_kind) p_constant_declarator.kind)
			{
				case production_kind.g_constant_declarator_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_identifier = (p_constant_declarator.m_identifier != null) ? new identifier (p_constant_declarator.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [1] = m_equ_op = (p_constant_declarator.m_equ_op != null) ? new SyntaxTreeToken (p_constant_declarator.m_equ_op) : null) != null) m_equ_op.parent = this;
					if ((children [2] = m_constant_expression = (p_constant_declarator.m_constant_expression != null) ? new constant_expression (p_constant_declarator.m_constant_expression) : null) != null) m_constant_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "constant_declarator" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new constant_declarator (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_identifier?.Dispose ();
			m_equ_op?.Dispose ();
			m_constant_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule constant-declarator

		// Content changing function(s) associated with production(s) of syntax rule constant-declarator

		//
		// Content changing function associated with following production(s)
		// constant-declarator -> identifier '=' constant-expression

		//

		public void change(identifier p_identifier, SyntaxTreeToken p_token, constant_expression p_constant_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_constant_declarator_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_identifier = p_identifier;
			children [1] = m_equ_op = p_token;
			children [2] = m_constant_expression = p_constant_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule constant-declarator
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_equ_op != null) && m_equ_op.checkInclusion (element) ||
				(m_constant_expression != null) && m_constant_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule constant-declarator

		//
		// emit production tree node associated with any production of syntax rule constant-declarator
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_constant_declarator_1:
					// emit syntax tree node associated with production
					// constant-declarator: identifier '=' constant-expression

					s += m_identifier.Emit (depth - 1);
					s += " ";
					s += m_equ_op.Emit (depth - 1);
					s += " ";
					s += m_constant_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule constant-declarator
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "constant_declarator (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_constant_declarator_1:
					// emit syntax tree node associated with production
					// constant-declarator: identifier '=' constant-expression

					s += m_identifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += "equ_op";
					s += ' ';
					s += m_constant_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule constant-declarator

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule constant-declarator with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			constant_declarator.production_kind kind = (constant_declarator.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case constant_declarator.production_kind.g_constant_declarator_1:
					// traverse syntax tree node associated with production
					// constant-declarator: identifier '=' constant-expression

						m_identifier.Visit (visitor, appData);
						m_equ_op.Visit (visitor, appData);
						m_constant_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_identifier?.reparent (this);
			m_equ_op?.reparent (this);
			m_constant_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule constant-declarator
		//

		public void _init ()
		{
			m_identifier = null;
			m_equ_op = null;
			m_constant_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule constant-declarator

		// counter of all nodes associated with syntax rule constant-declarator
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule constant-declarator
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_equ_op")] public SyntaxTreeToken m_equ_op { get; private set; }
		[DataMember (Name = "m_constant_expression")] public constant_expression m_constant_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule constant-declarator

		// delegate function (callback) prototype associated with syntax rule constant-declarator
		public delegate bool constant_declarator_Callback (SyntaxTreeCallbackReason reason, constant_declarator.production_kind kind, constant_declarator p_constant_declarator);

		// event associated with syntax rule constant-declarator
		public event constant_declarator_Callback constant_declarator_Event;

		// event trigger associated with syntax rule constant-declarator
		public bool Raise_constant_declarator_Event (SyntaxTreeCallbackReason reason, constant_declarator.production_kind kind, constant_declarator p_constant_declarator)
		{
			bool? status = constant_declarator_Event?.Invoke (reason, kind, p_constant_declarator);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule constant-declarator
		//
		// traverse syntax tree node associated with any production of syntax rule constant-declarator
		//

		public void Traverse (constant_declarator p_constant_declarator)
		{
			if (p_constant_declarator.isLocked())
				return;
			p_constant_declarator.dolock();
			constant_declarator.production_kind kind = (constant_declarator.production_kind) p_constant_declarator.kind;
			p_constant_declarator.turn_reset ();
			if (Raise_constant_declarator_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_constant_declarator))
			switch (kind)
			{
				case constant_declarator.production_kind.g_constant_declarator_1:
					// traverse syntax tree node associated with production
					// constant-declarator: identifier '=' constant-expression

					if (Raise_constant_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constant_declarator))
						Traverse (p_constant_declarator.m_identifier);
					p_constant_declarator.turn_inc ();
					if (Raise_constant_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constant_declarator))
						Traverse (p_constant_declarator.m_constant_expression);
					p_constant_declarator.turn_inc ();
					Raise_constant_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constant_declarator);
				break;
			}
			Raise_constant_declarator_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_constant_declarator);
			p_constant_declarator.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule constant-declarator
		//

		public void TraverseCommon (constant_declarator p_constant_declarator)
		{
			constant_declarator.production_kind kind = (constant_declarator.production_kind) p_constant_declarator.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_constant_declarator))
			switch (kind)
			{
				case constant_declarator.production_kind.g_constant_declarator_1:
					// traverse syntax tree node associated with production
					// constant-declarator: identifier '=' constant-expression

						TraverseCommon (p_constant_declarator.m_identifier);
						TraverseCommon (p_constant_declarator.m_equ_op);
						TraverseCommon (p_constant_declarator.m_constant_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_constant_declarator);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule constant-declarator

		//
		// create syntax tree node associated with production
		// constant-declarator: identifier '=' constant-expression

		//

		public constant_declarator constant_declarator_1 (identifier p_identifier, SyntaxTreeToken p_token, constant_expression p_constant_expression)
		{
			constant_declarator p_constant_declarator_ref = new constant_declarator(p_identifier, p_token, p_constant_expression);
			p_identifier.parent = p_constant_declarator_ref;
			p_token.parent = p_constant_declarator_ref;
			p_constant_expression.parent = p_constant_declarator_ref;
			Raise_constant_declarator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, constant_declarator.production_kind.g_constant_declarator_1, p_constant_declarator_ref);
			return p_constant_declarator_ref;
		}
		#endregion
	};
}
