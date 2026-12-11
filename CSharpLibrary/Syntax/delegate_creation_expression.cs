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
	// class associated with syntax rule delegate-creation-expression
	//

	[DataContract]
	public class	delegate_creation_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule delegate-creation-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule delegate-creation-expression
		{
			g_delegate_creation_expression_1 = 1,	// new delegate-type '(' expression ')'

		};
		#endregion
		#region production markers associated with the syntax rule delegate-creation-expression

		// markers associated with production: delegate-creation-expression -> new delegate-type '(' expression ')'

		public enum production_marker_1 : ushort
		{
			m_delegate_type,
			m_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule delegate-creation-expression

		// Constructor declaration(s) associated with production(s) of syntax rule delegate-creation-expression

		//
		// Constructor associated with the following production(s)
		// delegate-creation-expression -> new delegate-type '(' expression ')'

		//

		public delegate_creation_expression (SyntaxTreeToken p_token, delegate_type p_delegate_type, SyntaxTreeToken p_token_1, expression p_expression, SyntaxTreeToken p_token_2) : base ((uint) ProductionID._delegate_creation_expression_ID, (uint) production_kind.g_delegate_creation_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children[0] = m_new = p_token;
			children[1] = m_delegate_type = p_delegate_type;
			children[2] = m_lrb = p_token_1;
			children[3] = m_expression = p_expression;
			children[4] = m_rrb = p_token_2;
		}

		public delegate_creation_expression () { }

		// Copy constructor

		public delegate_creation_expression (delegate_creation_expression p_delegate_creation_expression) : base (p_delegate_creation_expression.id, p_delegate_creation_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_delegate_creation_expression.appInfo;
			switch ((production_kind) p_delegate_creation_expression.kind)
			{
				case production_kind.g_delegate_creation_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
					if ((children [0] = m_new = (p_delegate_creation_expression.m_new != null) ? new SyntaxTreeToken (p_delegate_creation_expression.m_new) : null) != null) m_new.parent = this;
					if ((children [1] = m_delegate_type = (p_delegate_creation_expression.m_delegate_type != null) ? new delegate_type (p_delegate_creation_expression.m_delegate_type) : null) != null) m_delegate_type.parent = this;
					if ((children [2] = m_lrb = (p_delegate_creation_expression.m_lrb != null) ? new SyntaxTreeToken (p_delegate_creation_expression.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [3] = m_expression = (p_delegate_creation_expression.m_expression != null) ? new expression (p_delegate_creation_expression.m_expression) : null) != null) m_expression.parent = this;
					if ((children [4] = m_rrb = (p_delegate_creation_expression.m_rrb != null) ? new SyntaxTreeToken (p_delegate_creation_expression.m_rrb) : null) != null) m_rrb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "delegate_creation_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new delegate_creation_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_new?.Dispose ();
			m_delegate_type?.Dispose ();
			m_lrb?.Dispose ();
			m_expression?.Dispose ();
			m_rrb?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule delegate-creation-expression

		// Content changing function(s) associated with production(s) of syntax rule delegate-creation-expression

		//
		// Content changing function associated with following production(s)
		// delegate-creation-expression -> new delegate-type '(' expression ')'

		//

		public void change(SyntaxTreeToken p_token, delegate_type p_delegate_type, SyntaxTreeToken p_token_1, expression p_expression, SyntaxTreeToken p_token_2)
		{
			_init ();
			this.kind = (uint) production_kind.g_delegate_creation_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children [0] = m_new = p_token;
			children [1] = m_delegate_type = p_delegate_type;
			children [2] = m_lrb = p_token_1;
			children [3] = m_expression = p_expression;
			children [4] = m_rrb = p_token_2;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule delegate-creation-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_new != null) && m_new.checkInclusion (element) ||
				(m_delegate_type != null) && m_delegate_type.checkInclusion (element) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule delegate-creation-expression

		//
		// emit production tree node associated with any production of syntax rule delegate-creation-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_delegate_creation_expression_1:
					// emit syntax tree node associated with production
					// delegate-creation-expression: new delegate-type '(' expression ')'

					s += m_new.Emit (depth - 1);
					s += " ";
					s += m_delegate_type.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_expression.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule delegate-creation-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "delegate_creation_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_delegate_creation_expression_1:
					// emit syntax tree node associated with production
					// delegate-creation-expression: new delegate-type '(' expression ')'

					s += "new";
					s += ' ';
					s += m_delegate_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += "lrb";
					s += ' ';
					s += m_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule delegate-creation-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule delegate-creation-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			delegate_creation_expression.production_kind kind = (delegate_creation_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case delegate_creation_expression.production_kind.g_delegate_creation_expression_1:
					// traverse syntax tree node associated with production
					// delegate-creation-expression: new delegate-type '(' expression ')'

						m_new.Visit (visitor, appData);
						m_delegate_type.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_expression.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_new?.reparent (this);
			m_delegate_type?.reparent (this);
			m_lrb?.reparent (this);
			m_expression?.reparent (this);
			m_rrb?.reparent (this);
		}

		//
		// initialize object associated with syntax rule delegate-creation-expression
		//

		public void _init ()
		{
			m_new = null;
			m_delegate_type = null;
			m_lrb = null;
			m_expression = null;
			m_rrb = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule delegate-creation-expression

		// counter of all nodes associated with syntax rule delegate-creation-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule delegate-creation-expression
		[DataMember (Name = "m_new")] public SyntaxTreeToken m_new { get; private set; }
		[DataMember (Name = "m_delegate_type")] public delegate_type m_delegate_type { get; private set; }
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule delegate-creation-expression

		// delegate function (callback) prototype associated with syntax rule delegate-creation-expression
		public delegate bool delegate_creation_expression_Callback (SyntaxTreeCallbackReason reason, delegate_creation_expression.production_kind kind, delegate_creation_expression p_delegate_creation_expression);

		// event associated with syntax rule delegate-creation-expression
		public event delegate_creation_expression_Callback delegate_creation_expression_Event;

		// event trigger associated with syntax rule delegate-creation-expression
		public bool Raise_delegate_creation_expression_Event (SyntaxTreeCallbackReason reason, delegate_creation_expression.production_kind kind, delegate_creation_expression p_delegate_creation_expression)
		{
			bool? status = delegate_creation_expression_Event?.Invoke (reason, kind, p_delegate_creation_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule delegate-creation-expression
		//
		// traverse syntax tree node associated with any production of syntax rule delegate-creation-expression
		//

		public void Traverse (delegate_creation_expression p_delegate_creation_expression)
		{
			if (p_delegate_creation_expression.isLocked())
				return;
			p_delegate_creation_expression.dolock();
			delegate_creation_expression.production_kind kind = (delegate_creation_expression.production_kind) p_delegate_creation_expression.kind;
			p_delegate_creation_expression.turn_reset ();
			if (Raise_delegate_creation_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_delegate_creation_expression))
			switch (kind)
			{
				case delegate_creation_expression.production_kind.g_delegate_creation_expression_1:
					// traverse syntax tree node associated with production
					// delegate-creation-expression: new delegate-type '(' expression ')'

					if (Raise_delegate_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_delegate_creation_expression))
						Traverse (p_delegate_creation_expression.m_delegate_type);
					p_delegate_creation_expression.turn_inc ();
					if (Raise_delegate_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_delegate_creation_expression))
						Traverse (p_delegate_creation_expression.m_expression);
					p_delegate_creation_expression.turn_inc ();
					Raise_delegate_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_delegate_creation_expression);
				break;
			}
			Raise_delegate_creation_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_delegate_creation_expression);
			p_delegate_creation_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule delegate-creation-expression
		//

		public void TraverseCommon (delegate_creation_expression p_delegate_creation_expression)
		{
			delegate_creation_expression.production_kind kind = (delegate_creation_expression.production_kind) p_delegate_creation_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_delegate_creation_expression))
			switch (kind)
			{
				case delegate_creation_expression.production_kind.g_delegate_creation_expression_1:
					// traverse syntax tree node associated with production
					// delegate-creation-expression: new delegate-type '(' expression ')'

						TraverseCommon (p_delegate_creation_expression.m_new);
						TraverseCommon (p_delegate_creation_expression.m_delegate_type);
						TraverseCommon (p_delegate_creation_expression.m_lrb);
						TraverseCommon (p_delegate_creation_expression.m_expression);
						TraverseCommon (p_delegate_creation_expression.m_rrb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_delegate_creation_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule delegate-creation-expression

		//
		// create syntax tree node associated with production
		// delegate-creation-expression: new delegate-type '(' expression ')'

		//

		public delegate_creation_expression delegate_creation_expression_1 (SyntaxTreeToken p_token, delegate_type p_delegate_type, SyntaxTreeToken p_token_1, expression p_expression, SyntaxTreeToken p_token_2)
		{
			delegate_creation_expression p_delegate_creation_expression_ref = new delegate_creation_expression(p_token, p_delegate_type, p_token_1, p_expression, p_token_2);
			p_token.parent = p_delegate_creation_expression_ref;
			p_delegate_type.parent = p_delegate_creation_expression_ref;
			p_token_1.parent = p_delegate_creation_expression_ref;
			p_expression.parent = p_delegate_creation_expression_ref;
			p_token_2.parent = p_delegate_creation_expression_ref;
			Raise_delegate_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, delegate_creation_expression.production_kind.g_delegate_creation_expression_1, p_delegate_creation_expression_ref);
			return p_delegate_creation_expression_ref;
		}
		#endregion
	};
}
