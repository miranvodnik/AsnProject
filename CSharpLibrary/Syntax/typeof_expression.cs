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
	// class associated with syntax rule typeof-expression
	//

	[DataContract]
	public class	typeof_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule typeof-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule typeof-expression
		{
			g_typeof_expression_1 = 1,	// typeof '(' type ')'

			g_typeof_expression_2 = 2,	// typeof '(' unbound-type-name ')'

			g_typeof_expression_3 = 3,	// typeof '(' void ')'

		};
		#endregion
		#region production markers associated with the syntax rule typeof-expression

		// markers associated with production: typeof-expression -> typeof '(' type ')'

		public enum production_marker_1 : ushort
		{
			m_type,
			final
		};

		// markers associated with production: typeof-expression -> typeof '(' unbound-type-name ')'

		public enum production_marker_2 : ushort
		{
			m_unbound_type_name,
			final
		};

		// markers associated with production: typeof-expression -> typeof '(' void ')'

		public enum production_marker_3 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule typeof-expression

		// Constructor declaration(s) associated with production(s) of syntax rule typeof-expression

		//
		// Constructor associated with the following production(s)
		// typeof-expression -> typeof '(' type ')'

		//

		public typeof_expression (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, type p_type, SyntaxTreeToken p_token_2) : base ((uint) ProductionID._typeof_expression_ID, (uint) production_kind.g_typeof_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_typeof = p_token;
			children[1] = m_lrb = p_token_1;
			children[2] = m_type = p_type;
			children[3] = m_rrb = p_token_2;
		}

		//
		// Constructor associated with the following production(s)
		// typeof-expression -> typeof '(' unbound-type-name ')'

		//

		public typeof_expression (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, unbound_type_name p_unbound_type_name, SyntaxTreeToken p_token_2) : base ((uint) ProductionID._typeof_expression_ID, (uint) production_kind.g_typeof_expression_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_typeof = p_token;
			children[1] = m_lrb = p_token_1;
			children[2] = m_unbound_type_name = p_unbound_type_name;
			children[3] = m_rrb = p_token_2;
		}

		//
		// Constructor associated with the following production(s)
		// typeof-expression -> typeof '(' void ')'

		//

		public typeof_expression (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, SyntaxTreeToken p_token_2, SyntaxTreeToken p_token_3) : base ((uint) ProductionID._typeof_expression_ID, (uint) production_kind.g_typeof_expression_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_typeof = p_token;
			children[1] = m_lrb = p_token_1;
			children[2] = m_void = p_token_2;
			children[3] = m_rrb = p_token_3;
		}

		public typeof_expression () { }

		// Copy constructor

		public typeof_expression (typeof_expression p_typeof_expression) : base (p_typeof_expression.id, p_typeof_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_typeof_expression.appInfo;
			switch ((production_kind) p_typeof_expression.kind)
			{
				case production_kind.g_typeof_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_typeof = (p_typeof_expression.m_typeof != null) ? new SyntaxTreeToken (p_typeof_expression.m_typeof) : null) != null) m_typeof.parent = this;
					if ((children [1] = m_lrb = (p_typeof_expression.m_lrb != null) ? new SyntaxTreeToken (p_typeof_expression.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [2] = m_type = (p_typeof_expression.m_type != null) ? new type (p_typeof_expression.m_type) : null) != null) m_type.parent = this;
					if ((children [3] = m_rrb = (p_typeof_expression.m_rrb != null) ? new SyntaxTreeToken (p_typeof_expression.m_rrb) : null) != null) m_rrb.parent = this;
					break;
				case production_kind.g_typeof_expression_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_typeof = (p_typeof_expression.m_typeof != null) ? new SyntaxTreeToken (p_typeof_expression.m_typeof) : null) != null) m_typeof.parent = this;
					if ((children [1] = m_lrb = (p_typeof_expression.m_lrb != null) ? new SyntaxTreeToken (p_typeof_expression.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [2] = m_unbound_type_name = (p_typeof_expression.m_unbound_type_name != null) ? new unbound_type_name (p_typeof_expression.m_unbound_type_name) : null) != null) m_unbound_type_name.parent = this;
					if ((children [3] = m_rrb = (p_typeof_expression.m_rrb != null) ? new SyntaxTreeToken (p_typeof_expression.m_rrb) : null) != null) m_rrb.parent = this;
					break;
				case production_kind.g_typeof_expression_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_typeof = (p_typeof_expression.m_typeof != null) ? new SyntaxTreeToken (p_typeof_expression.m_typeof) : null) != null) m_typeof.parent = this;
					if ((children [1] = m_lrb = (p_typeof_expression.m_lrb != null) ? new SyntaxTreeToken (p_typeof_expression.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [2] = m_void = (p_typeof_expression.m_void != null) ? new SyntaxTreeToken (p_typeof_expression.m_void) : null) != null) m_void.parent = this;
					if ((children [3] = m_rrb = (p_typeof_expression.m_rrb != null) ? new SyntaxTreeToken (p_typeof_expression.m_rrb) : null) != null) m_rrb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "typeof_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new typeof_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_typeof?.Dispose ();
			m_lrb?.Dispose ();
			m_type?.Dispose ();
			m_rrb?.Dispose ();
			m_unbound_type_name?.Dispose ();
			m_void?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule typeof-expression

		// Content changing function(s) associated with production(s) of syntax rule typeof-expression

		//
		// Content changing function associated with following production(s)
		// typeof-expression -> typeof '(' type ')'

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, type p_type, SyntaxTreeToken p_token_2)
		{
			_init ();
			this.kind = (uint) production_kind.g_typeof_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_typeof = p_token;
			children [1] = m_lrb = p_token_1;
			children [2] = m_type = p_type;
			children [3] = m_rrb = p_token_2;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// typeof-expression -> typeof '(' unbound-type-name ')'

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, unbound_type_name p_unbound_type_name, SyntaxTreeToken p_token_2)
		{
			_init ();
			this.kind = (uint) production_kind.g_typeof_expression_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_typeof = p_token;
			children [1] = m_lrb = p_token_1;
			children [2] = m_unbound_type_name = p_unbound_type_name;
			children [3] = m_rrb = p_token_2;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// typeof-expression -> typeof '(' void ')'

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, SyntaxTreeToken p_token_2, SyntaxTreeToken p_token_3)
		{
			_init ();
			this.kind = (uint) production_kind.g_typeof_expression_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_typeof = p_token;
			children [1] = m_lrb = p_token_1;
			children [2] = m_void = p_token_2;
			children [3] = m_rrb = p_token_3;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule typeof-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_typeof != null) && m_typeof.checkInclusion (element) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_type != null) && m_type.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				(m_unbound_type_name != null) && m_unbound_type_name.checkInclusion (element) ||
				(m_void != null) && m_void.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule typeof-expression

		//
		// emit production tree node associated with any production of syntax rule typeof-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_typeof_expression_1:
					// emit syntax tree node associated with production
					// typeof-expression: typeof '(' type ')'

					s += m_typeof.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_type.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
				break;
				case production_kind.g_typeof_expression_2:
					// emit syntax tree node associated with production
					// typeof-expression: typeof '(' unbound-type-name ')'

					s += m_typeof.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_unbound_type_name.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
				break;
				case production_kind.g_typeof_expression_3:
					// emit syntax tree node associated with production
					// typeof-expression: typeof '(' void ')'

					s += m_typeof.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_void.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule typeof-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "typeof_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_typeof_expression_1:
					// emit syntax tree node associated with production
					// typeof-expression: typeof '(' type ')'

					s += "typeof";
					s += ' ';
					s += "lrb";
					s += ' ';
					s += m_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
				break;
				case production_kind.g_typeof_expression_2:
					// emit syntax tree node associated with production
					// typeof-expression: typeof '(' unbound-type-name ')'

					s += "typeof";
					s += ' ';
					s += "lrb";
					s += ' ';
					s += m_unbound_type_name.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
				break;
				case production_kind.g_typeof_expression_3:
					// emit syntax tree node associated with production
					// typeof-expression: typeof '(' void ')'

					s += "typeof";
					s += ' ';
					s += "lrb";
					s += ' ';
					s += "void";
					s += ' ';
					s += "rrb";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule typeof-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule typeof-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			typeof_expression.production_kind kind = (typeof_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case typeof_expression.production_kind.g_typeof_expression_1:
					// traverse syntax tree node associated with production
					// typeof-expression: typeof '(' type ')'

						m_typeof.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_type.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
				break;
				case typeof_expression.production_kind.g_typeof_expression_2:
					// traverse syntax tree node associated with production
					// typeof-expression: typeof '(' unbound-type-name ')'

						m_typeof.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_unbound_type_name.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
				break;
				case typeof_expression.production_kind.g_typeof_expression_3:
					// traverse syntax tree node associated with production
					// typeof-expression: typeof '(' void ')'

						m_typeof.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_void.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_typeof?.reparent (this);
			m_lrb?.reparent (this);
			m_type?.reparent (this);
			m_rrb?.reparent (this);
			m_unbound_type_name?.reparent (this);
			m_void?.reparent (this);
		}

		//
		// initialize object associated with syntax rule typeof-expression
		//

		public void _init ()
		{
			m_typeof = null;
			m_lrb = null;
			m_type = null;
			m_rrb = null;
			m_unbound_type_name = null;
			m_void = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule typeof-expression

		// counter of all nodes associated with syntax rule typeof-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule typeof-expression
		[DataMember (Name = "m_typeof")] public SyntaxTreeToken m_typeof { get; private set; }
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_type")] public type m_type { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		[DataMember (Name = "m_unbound_type_name")] public unbound_type_name m_unbound_type_name { get; private set; }
		[DataMember (Name = "m_void")] public SyntaxTreeToken m_void { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule typeof-expression

		// delegate function (callback) prototype associated with syntax rule typeof-expression
		public delegate bool typeof_expression_Callback (SyntaxTreeCallbackReason reason, typeof_expression.production_kind kind, typeof_expression p_typeof_expression);

		// event associated with syntax rule typeof-expression
		public event typeof_expression_Callback typeof_expression_Event;

		// event trigger associated with syntax rule typeof-expression
		public bool Raise_typeof_expression_Event (SyntaxTreeCallbackReason reason, typeof_expression.production_kind kind, typeof_expression p_typeof_expression)
		{
			bool? status = typeof_expression_Event?.Invoke (reason, kind, p_typeof_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule typeof-expression
		//
		// traverse syntax tree node associated with any production of syntax rule typeof-expression
		//

		public void Traverse (typeof_expression p_typeof_expression)
		{
			if (p_typeof_expression.isLocked())
				return;
			p_typeof_expression.dolock();
			typeof_expression.production_kind kind = (typeof_expression.production_kind) p_typeof_expression.kind;
			p_typeof_expression.turn_reset ();
			if (Raise_typeof_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_typeof_expression))
			switch (kind)
			{
				case typeof_expression.production_kind.g_typeof_expression_1:
					// traverse syntax tree node associated with production
					// typeof-expression: typeof '(' type ')'

					if (Raise_typeof_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_typeof_expression))
						Traverse (p_typeof_expression.m_type);
					p_typeof_expression.turn_inc ();
					Raise_typeof_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_typeof_expression);
				break;
				case typeof_expression.production_kind.g_typeof_expression_2:
					// traverse syntax tree node associated with production
					// typeof-expression: typeof '(' unbound-type-name ')'

					if (Raise_typeof_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_typeof_expression))
						Traverse (p_typeof_expression.m_unbound_type_name);
					p_typeof_expression.turn_inc ();
					Raise_typeof_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_typeof_expression);
				break;
				case typeof_expression.production_kind.g_typeof_expression_3:
					// traverse syntax tree node associated with production
					// typeof-expression: typeof '(' void ')'

				break;
			}
			Raise_typeof_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_typeof_expression);
			p_typeof_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule typeof-expression
		//

		public void TraverseCommon (typeof_expression p_typeof_expression)
		{
			typeof_expression.production_kind kind = (typeof_expression.production_kind) p_typeof_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_typeof_expression))
			switch (kind)
			{
				case typeof_expression.production_kind.g_typeof_expression_1:
					// traverse syntax tree node associated with production
					// typeof-expression: typeof '(' type ')'

						TraverseCommon (p_typeof_expression.m_typeof);
						TraverseCommon (p_typeof_expression.m_lrb);
						TraverseCommon (p_typeof_expression.m_type);
						TraverseCommon (p_typeof_expression.m_rrb);
				break;
				case typeof_expression.production_kind.g_typeof_expression_2:
					// traverse syntax tree node associated with production
					// typeof-expression: typeof '(' unbound-type-name ')'

						TraverseCommon (p_typeof_expression.m_typeof);
						TraverseCommon (p_typeof_expression.m_lrb);
						TraverseCommon (p_typeof_expression.m_unbound_type_name);
						TraverseCommon (p_typeof_expression.m_rrb);
				break;
				case typeof_expression.production_kind.g_typeof_expression_3:
					// traverse syntax tree node associated with production
					// typeof-expression: typeof '(' void ')'

						TraverseCommon (p_typeof_expression.m_typeof);
						TraverseCommon (p_typeof_expression.m_lrb);
						TraverseCommon (p_typeof_expression.m_void);
						TraverseCommon (p_typeof_expression.m_rrb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_typeof_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule typeof-expression

		//
		// create syntax tree node associated with production
		// typeof-expression: typeof '(' type ')'

		//

		public typeof_expression typeof_expression_1 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, type p_type, SyntaxTreeToken p_token_2)
		{
			typeof_expression p_typeof_expression_ref = new typeof_expression(p_token, p_token_1, p_type, p_token_2);
			p_token.parent = p_typeof_expression_ref;
			p_token_1.parent = p_typeof_expression_ref;
			p_type.parent = p_typeof_expression_ref;
			p_token_2.parent = p_typeof_expression_ref;
			Raise_typeof_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, typeof_expression.production_kind.g_typeof_expression_1, p_typeof_expression_ref);
			return p_typeof_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// typeof-expression: typeof '(' unbound-type-name ')'

		//

		public typeof_expression typeof_expression_2 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, unbound_type_name p_unbound_type_name, SyntaxTreeToken p_token_2)
		{
			typeof_expression p_typeof_expression_ref = new typeof_expression(p_token, p_token_1, p_unbound_type_name, p_token_2);
			p_token.parent = p_typeof_expression_ref;
			p_token_1.parent = p_typeof_expression_ref;
			p_unbound_type_name.parent = p_typeof_expression_ref;
			p_token_2.parent = p_typeof_expression_ref;
			Raise_typeof_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, typeof_expression.production_kind.g_typeof_expression_2, p_typeof_expression_ref);
			return p_typeof_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// typeof-expression: typeof '(' void ')'

		//

		public typeof_expression typeof_expression_3 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, SyntaxTreeToken p_token_2, SyntaxTreeToken p_token_3)
		{
			typeof_expression p_typeof_expression_ref = new typeof_expression(p_token, p_token_1, p_token_2, p_token_3);
			p_token.parent = p_typeof_expression_ref;
			p_token_1.parent = p_typeof_expression_ref;
			p_token_2.parent = p_typeof_expression_ref;
			p_token_3.parent = p_typeof_expression_ref;
			Raise_typeof_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, typeof_expression.production_kind.g_typeof_expression_3, p_typeof_expression_ref);
			return p_typeof_expression_ref;
		}
		#endregion
	};
}
