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
	// class associated with syntax rule fixed-size-buffer-declarator
	//

	[DataContract]
	public class	fixed_size_buffer_declarator : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule fixed-size-buffer-declarator
		public enum production_kind : ushort	// enumerated production(s) of syntax rule fixed-size-buffer-declarator
		{
			g_fixed_size_buffer_declarator_1 = 1,	// identifier '[' constant-expression ']'

		};
		#endregion
		#region production markers associated with the syntax rule fixed-size-buffer-declarator

		// markers associated with production: fixed-size-buffer-declarator -> identifier '[' constant-expression ']'

		public enum production_marker_1 : ushort
		{
			m_identifier,
			m_constant_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule fixed-size-buffer-declarator

		// Constructor declaration(s) associated with production(s) of syntax rule fixed-size-buffer-declarator

		//
		// Constructor associated with the following production(s)
		// fixed-size-buffer-declarator -> identifier '[' constant-expression ']'

		//

		public fixed_size_buffer_declarator (identifier p_identifier, SyntaxTreeToken p_token, constant_expression p_constant_expression, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._fixed_size_buffer_declarator_ID, (uint) production_kind.g_fixed_size_buffer_declarator_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_identifier = p_identifier;
			children[1] = m_lab = p_token;
			children[2] = m_constant_expression = p_constant_expression;
			children[3] = m_rab = p_token_1;
		}

		public fixed_size_buffer_declarator () { }

		// Copy constructor

		public fixed_size_buffer_declarator (fixed_size_buffer_declarator p_fixed_size_buffer_declarator) : base (p_fixed_size_buffer_declarator.id, p_fixed_size_buffer_declarator.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_fixed_size_buffer_declarator.appInfo;
			switch ((production_kind) p_fixed_size_buffer_declarator.kind)
			{
				case production_kind.g_fixed_size_buffer_declarator_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_identifier = (p_fixed_size_buffer_declarator.m_identifier != null) ? new identifier (p_fixed_size_buffer_declarator.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [1] = m_lab = (p_fixed_size_buffer_declarator.m_lab != null) ? new SyntaxTreeToken (p_fixed_size_buffer_declarator.m_lab) : null) != null) m_lab.parent = this;
					if ((children [2] = m_constant_expression = (p_fixed_size_buffer_declarator.m_constant_expression != null) ? new constant_expression (p_fixed_size_buffer_declarator.m_constant_expression) : null) != null) m_constant_expression.parent = this;
					if ((children [3] = m_rab = (p_fixed_size_buffer_declarator.m_rab != null) ? new SyntaxTreeToken (p_fixed_size_buffer_declarator.m_rab) : null) != null) m_rab.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "fixed_size_buffer_declarator" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new fixed_size_buffer_declarator (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_identifier?.Dispose ();
			m_lab?.Dispose ();
			m_constant_expression?.Dispose ();
			m_rab?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule fixed-size-buffer-declarator

		// Content changing function(s) associated with production(s) of syntax rule fixed-size-buffer-declarator

		//
		// Content changing function associated with following production(s)
		// fixed-size-buffer-declarator -> identifier '[' constant-expression ']'

		//

		public void change(identifier p_identifier, SyntaxTreeToken p_token, constant_expression p_constant_expression, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_fixed_size_buffer_declarator_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_identifier = p_identifier;
			children [1] = m_lab = p_token;
			children [2] = m_constant_expression = p_constant_expression;
			children [3] = m_rab = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule fixed-size-buffer-declarator
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_lab != null) && m_lab.checkInclusion (element) ||
				(m_constant_expression != null) && m_constant_expression.checkInclusion (element) ||
				(m_rab != null) && m_rab.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule fixed-size-buffer-declarator

		//
		// emit production tree node associated with any production of syntax rule fixed-size-buffer-declarator
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_fixed_size_buffer_declarator_1:
					// emit syntax tree node associated with production
					// fixed-size-buffer-declarator: identifier '[' constant-expression ']'

					s += m_identifier.Emit (depth - 1);
					s += " ";
					s += m_lab.Emit (depth - 1);
					s += " ";
					s += m_constant_expression.Emit (depth - 1);
					s += " ";
					s += m_rab.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule fixed-size-buffer-declarator
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "fixed_size_buffer_declarator (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_fixed_size_buffer_declarator_1:
					// emit syntax tree node associated with production
					// fixed-size-buffer-declarator: identifier '[' constant-expression ']'

					s += m_identifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += "lab";
					s += ' ';
					s += m_constant_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rab";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule fixed-size-buffer-declarator

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule fixed-size-buffer-declarator with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			fixed_size_buffer_declarator.production_kind kind = (fixed_size_buffer_declarator.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case fixed_size_buffer_declarator.production_kind.g_fixed_size_buffer_declarator_1:
					// traverse syntax tree node associated with production
					// fixed-size-buffer-declarator: identifier '[' constant-expression ']'

						m_identifier.Visit (visitor, appData);
						m_lab.Visit (visitor, appData);
						m_constant_expression.Visit (visitor, appData);
						m_rab.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_identifier?.reparent (this);
			m_lab?.reparent (this);
			m_constant_expression?.reparent (this);
			m_rab?.reparent (this);
		}

		//
		// initialize object associated with syntax rule fixed-size-buffer-declarator
		//

		public void _init ()
		{
			m_identifier = null;
			m_lab = null;
			m_constant_expression = null;
			m_rab = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule fixed-size-buffer-declarator

		// counter of all nodes associated with syntax rule fixed-size-buffer-declarator
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule fixed-size-buffer-declarator
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_lab")] public SyntaxTreeToken m_lab { get; private set; }
		[DataMember (Name = "m_constant_expression")] public constant_expression m_constant_expression { get; private set; }
		[DataMember (Name = "m_rab")] public SyntaxTreeToken m_rab { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule fixed-size-buffer-declarator

		// delegate function (callback) prototype associated with syntax rule fixed-size-buffer-declarator
		public delegate bool fixed_size_buffer_declarator_Callback (SyntaxTreeCallbackReason reason, fixed_size_buffer_declarator.production_kind kind, fixed_size_buffer_declarator p_fixed_size_buffer_declarator);

		// event associated with syntax rule fixed-size-buffer-declarator
		public event fixed_size_buffer_declarator_Callback fixed_size_buffer_declarator_Event;

		// event trigger associated with syntax rule fixed-size-buffer-declarator
		public bool Raise_fixed_size_buffer_declarator_Event (SyntaxTreeCallbackReason reason, fixed_size_buffer_declarator.production_kind kind, fixed_size_buffer_declarator p_fixed_size_buffer_declarator)
		{
			bool? status = fixed_size_buffer_declarator_Event?.Invoke (reason, kind, p_fixed_size_buffer_declarator);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule fixed-size-buffer-declarator
		//
		// traverse syntax tree node associated with any production of syntax rule fixed-size-buffer-declarator
		//

		public void Traverse (fixed_size_buffer_declarator p_fixed_size_buffer_declarator)
		{
			if (p_fixed_size_buffer_declarator.isLocked())
				return;
			p_fixed_size_buffer_declarator.dolock();
			fixed_size_buffer_declarator.production_kind kind = (fixed_size_buffer_declarator.production_kind) p_fixed_size_buffer_declarator.kind;
			p_fixed_size_buffer_declarator.turn_reset ();
			if (Raise_fixed_size_buffer_declarator_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_fixed_size_buffer_declarator))
			switch (kind)
			{
				case fixed_size_buffer_declarator.production_kind.g_fixed_size_buffer_declarator_1:
					// traverse syntax tree node associated with production
					// fixed-size-buffer-declarator: identifier '[' constant-expression ']'

					if (Raise_fixed_size_buffer_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_fixed_size_buffer_declarator))
						Traverse (p_fixed_size_buffer_declarator.m_identifier);
					p_fixed_size_buffer_declarator.turn_inc ();
					if (Raise_fixed_size_buffer_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_fixed_size_buffer_declarator))
						Traverse (p_fixed_size_buffer_declarator.m_constant_expression);
					p_fixed_size_buffer_declarator.turn_inc ();
					Raise_fixed_size_buffer_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_fixed_size_buffer_declarator);
				break;
			}
			Raise_fixed_size_buffer_declarator_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_fixed_size_buffer_declarator);
			p_fixed_size_buffer_declarator.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule fixed-size-buffer-declarator
		//

		public void TraverseCommon (fixed_size_buffer_declarator p_fixed_size_buffer_declarator)
		{
			fixed_size_buffer_declarator.production_kind kind = (fixed_size_buffer_declarator.production_kind) p_fixed_size_buffer_declarator.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_fixed_size_buffer_declarator))
			switch (kind)
			{
				case fixed_size_buffer_declarator.production_kind.g_fixed_size_buffer_declarator_1:
					// traverse syntax tree node associated with production
					// fixed-size-buffer-declarator: identifier '[' constant-expression ']'

						TraverseCommon (p_fixed_size_buffer_declarator.m_identifier);
						TraverseCommon (p_fixed_size_buffer_declarator.m_lab);
						TraverseCommon (p_fixed_size_buffer_declarator.m_constant_expression);
						TraverseCommon (p_fixed_size_buffer_declarator.m_rab);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_fixed_size_buffer_declarator);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule fixed-size-buffer-declarator

		//
		// create syntax tree node associated with production
		// fixed-size-buffer-declarator: identifier '[' constant-expression ']'

		//

		public fixed_size_buffer_declarator fixed_size_buffer_declarator_1 (identifier p_identifier, SyntaxTreeToken p_token, constant_expression p_constant_expression, SyntaxTreeToken p_token_1)
		{
			fixed_size_buffer_declarator p_fixed_size_buffer_declarator_ref = new fixed_size_buffer_declarator(p_identifier, p_token, p_constant_expression, p_token_1);
			p_identifier.parent = p_fixed_size_buffer_declarator_ref;
			p_token.parent = p_fixed_size_buffer_declarator_ref;
			p_constant_expression.parent = p_fixed_size_buffer_declarator_ref;
			p_token_1.parent = p_fixed_size_buffer_declarator_ref;
			Raise_fixed_size_buffer_declarator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, fixed_size_buffer_declarator.production_kind.g_fixed_size_buffer_declarator_1, p_fixed_size_buffer_declarator_ref);
			return p_fixed_size_buffer_declarator_ref;
		}
		#endregion
	};
}
