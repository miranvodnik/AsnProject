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
	// class associated with syntax rule named-argument
	//

	[DataContract]
	public class	named_argument : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule named-argument
		public enum production_kind : ushort	// enumerated production(s) of syntax rule named-argument
		{
			g_named_argument_1 = 1,	// identifier '=' attribute-argument-expression

		};
		#endregion
		#region production markers associated with the syntax rule named-argument

		// markers associated with production: named-argument -> identifier '=' attribute-argument-expression

		public enum production_marker_1 : ushort
		{
			m_identifier,
			m_attribute_argument_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule named-argument

		// Constructor declaration(s) associated with production(s) of syntax rule named-argument

		//
		// Constructor associated with the following production(s)
		// named-argument -> identifier '=' attribute-argument-expression

		//

		public named_argument (identifier p_identifier, SyntaxTreeToken p_token, attribute_argument_expression p_attribute_argument_expression) : base ((uint) ProductionID._named_argument_ID, (uint) production_kind.g_named_argument_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_identifier = p_identifier;
			children[1] = m_equ_op = p_token;
			children[2] = m_attribute_argument_expression = p_attribute_argument_expression;
		}

		public named_argument () { }

		// Copy constructor

		public named_argument (named_argument p_named_argument) : base (p_named_argument.id, p_named_argument.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_named_argument.appInfo;
			switch ((production_kind) p_named_argument.kind)
			{
				case production_kind.g_named_argument_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_identifier = (p_named_argument.m_identifier != null) ? new identifier (p_named_argument.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [1] = m_equ_op = (p_named_argument.m_equ_op != null) ? new SyntaxTreeToken (p_named_argument.m_equ_op) : null) != null) m_equ_op.parent = this;
					if ((children [2] = m_attribute_argument_expression = (p_named_argument.m_attribute_argument_expression != null) ? new attribute_argument_expression (p_named_argument.m_attribute_argument_expression) : null) != null) m_attribute_argument_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "named_argument" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new named_argument (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_identifier?.Dispose ();
			m_equ_op?.Dispose ();
			m_attribute_argument_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule named-argument

		// Content changing function(s) associated with production(s) of syntax rule named-argument

		//
		// Content changing function associated with following production(s)
		// named-argument -> identifier '=' attribute-argument-expression

		//

		public void change(identifier p_identifier, SyntaxTreeToken p_token, attribute_argument_expression p_attribute_argument_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_named_argument_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_identifier = p_identifier;
			children [1] = m_equ_op = p_token;
			children [2] = m_attribute_argument_expression = p_attribute_argument_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule named-argument
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_equ_op != null) && m_equ_op.checkInclusion (element) ||
				(m_attribute_argument_expression != null) && m_attribute_argument_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule named-argument

		//
		// emit production tree node associated with any production of syntax rule named-argument
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_named_argument_1:
					// emit syntax tree node associated with production
					// named-argument: identifier '=' attribute-argument-expression

					s += m_identifier.Emit (depth - 1);
					s += " ";
					s += m_equ_op.Emit (depth - 1);
					s += " ";
					s += m_attribute_argument_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule named-argument
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "named_argument (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_named_argument_1:
					// emit syntax tree node associated with production
					// named-argument: identifier '=' attribute-argument-expression

					s += m_identifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += "equ_op";
					s += ' ';
					s += m_attribute_argument_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule named-argument

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule named-argument with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			named_argument.production_kind kind = (named_argument.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case named_argument.production_kind.g_named_argument_1:
					// traverse syntax tree node associated with production
					// named-argument: identifier '=' attribute-argument-expression

						m_identifier.Visit (visitor, appData);
						m_equ_op.Visit (visitor, appData);
						m_attribute_argument_expression.Visit (visitor, appData);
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
			m_attribute_argument_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule named-argument
		//

		public void _init ()
		{
			m_identifier = null;
			m_equ_op = null;
			m_attribute_argument_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule named-argument

		// counter of all nodes associated with syntax rule named-argument
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule named-argument
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_equ_op")] public SyntaxTreeToken m_equ_op { get; private set; }
		[DataMember (Name = "m_attribute_argument_expression")] public attribute_argument_expression m_attribute_argument_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule named-argument

		// delegate function (callback) prototype associated with syntax rule named-argument
		public delegate bool named_argument_Callback (SyntaxTreeCallbackReason reason, named_argument.production_kind kind, named_argument p_named_argument);

		// event associated with syntax rule named-argument
		public event named_argument_Callback named_argument_Event;

		// event trigger associated with syntax rule named-argument
		public bool Raise_named_argument_Event (SyntaxTreeCallbackReason reason, named_argument.production_kind kind, named_argument p_named_argument)
		{
			bool? status = named_argument_Event?.Invoke (reason, kind, p_named_argument);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule named-argument
		//
		// traverse syntax tree node associated with any production of syntax rule named-argument
		//

		public void Traverse (named_argument p_named_argument)
		{
			if (p_named_argument.isLocked())
				return;
			p_named_argument.dolock();
			named_argument.production_kind kind = (named_argument.production_kind) p_named_argument.kind;
			p_named_argument.turn_reset ();
			if (Raise_named_argument_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_named_argument))
			switch (kind)
			{
				case named_argument.production_kind.g_named_argument_1:
					// traverse syntax tree node associated with production
					// named-argument: identifier '=' attribute-argument-expression

					if (Raise_named_argument_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_named_argument))
						Traverse (p_named_argument.m_identifier);
					p_named_argument.turn_inc ();
					if (Raise_named_argument_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_named_argument))
						Traverse (p_named_argument.m_attribute_argument_expression);
					p_named_argument.turn_inc ();
					Raise_named_argument_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_named_argument);
				break;
			}
			Raise_named_argument_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_named_argument);
			p_named_argument.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule named-argument
		//

		public void TraverseCommon (named_argument p_named_argument)
		{
			named_argument.production_kind kind = (named_argument.production_kind) p_named_argument.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_named_argument))
			switch (kind)
			{
				case named_argument.production_kind.g_named_argument_1:
					// traverse syntax tree node associated with production
					// named-argument: identifier '=' attribute-argument-expression

						TraverseCommon (p_named_argument.m_identifier);
						TraverseCommon (p_named_argument.m_equ_op);
						TraverseCommon (p_named_argument.m_attribute_argument_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_named_argument);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule named-argument

		//
		// create syntax tree node associated with production
		// named-argument: identifier '=' attribute-argument-expression

		//

		public named_argument named_argument_1 (identifier p_identifier, SyntaxTreeToken p_token, attribute_argument_expression p_attribute_argument_expression)
		{
			named_argument p_named_argument_ref = new named_argument(p_identifier, p_token, p_attribute_argument_expression);
			p_identifier.parent = p_named_argument_ref;
			p_token.parent = p_named_argument_ref;
			p_attribute_argument_expression.parent = p_named_argument_ref;
			Raise_named_argument_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, named_argument.production_kind.g_named_argument_1, p_named_argument_ref);
			return p_named_argument_ref;
		}
		#endregion
	};
}
