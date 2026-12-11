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
	// class associated with syntax rule default-value-expression-body-optional
	//

	[DataContract]
	public class	default_value_expression_body_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule default-value-expression-body-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule default-value-expression-body-optional
		{
			g_default_value_expression_body_optional_1 = 1,	// %empty

			g_default_value_expression_body_optional_2 = 2,	// default-value-expression-body

		};
		#endregion
		#region production markers associated with the syntax rule default-value-expression-body-optional

		// markers associated with production: default-value-expression-body-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: default-value-expression-body-optional -> default-value-expression-body

		public enum production_marker_2 : ushort
		{
			m_default_value_expression_body,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule default-value-expression-body-optional

		// Constructor declaration(s) associated with production(s) of syntax rule default-value-expression-body-optional

		//
		// Constructor associated with the following production(s)
		// default-value-expression-body-optional -> %empty

		//

		public default_value_expression_body_optional () : base ((uint) ProductionID._default_value_expression_body_optional_ID, (uint) production_kind.g_default_value_expression_body_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// default-value-expression-body-optional -> default-value-expression-body

		//

		public default_value_expression_body_optional (default_value_expression_body p_default_value_expression_body) : base ((uint) ProductionID._default_value_expression_body_optional_ID, (uint) production_kind.g_default_value_expression_body_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_default_value_expression_body = p_default_value_expression_body;
		}

		// Copy constructor

		public default_value_expression_body_optional (default_value_expression_body_optional p_default_value_expression_body_optional) : base (p_default_value_expression_body_optional.id, p_default_value_expression_body_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_default_value_expression_body_optional.appInfo;
			switch ((production_kind) p_default_value_expression_body_optional.kind)
			{
				case production_kind.g_default_value_expression_body_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_default_value_expression_body_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_default_value_expression_body = (p_default_value_expression_body_optional.m_default_value_expression_body != null) ? new default_value_expression_body (p_default_value_expression_body_optional.m_default_value_expression_body) : null) != null) m_default_value_expression_body.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "default_value_expression_body_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new default_value_expression_body_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_default_value_expression_body?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule default-value-expression-body-optional

		// Content changing function(s) associated with production(s) of syntax rule default-value-expression-body-optional

		//
		// Content changing function associated with following production(s)
		// default-value-expression-body-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_default_value_expression_body_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// default-value-expression-body-optional -> default-value-expression-body

		//

		public void change(default_value_expression_body p_default_value_expression_body)
		{
			_init ();
			this.kind = (uint) production_kind.g_default_value_expression_body_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_default_value_expression_body = p_default_value_expression_body;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule default-value-expression-body-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_default_value_expression_body != null) && m_default_value_expression_body.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule default-value-expression-body-optional

		//
		// emit production tree node associated with any production of syntax rule default-value-expression-body-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_default_value_expression_body_optional_1:
					// emit syntax tree node associated with production
					// default-value-expression-body-optional: %empty

				break;
				case production_kind.g_default_value_expression_body_optional_2:
					// emit syntax tree node associated with production
					// default-value-expression-body-optional: default-value-expression-body

					s += m_default_value_expression_body.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule default-value-expression-body-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "default_value_expression_body_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_default_value_expression_body_optional_1:
					// emit syntax tree node associated with production
					// default-value-expression-body-optional: %empty

				break;
				case production_kind.g_default_value_expression_body_optional_2:
					// emit syntax tree node associated with production
					// default-value-expression-body-optional: default-value-expression-body

					s += m_default_value_expression_body.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule default-value-expression-body-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule default-value-expression-body-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			default_value_expression_body_optional.production_kind kind = (default_value_expression_body_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case default_value_expression_body_optional.production_kind.g_default_value_expression_body_optional_1:
					// traverse syntax tree node associated with production
					// default-value-expression-body-optional: %empty

				break;
				case default_value_expression_body_optional.production_kind.g_default_value_expression_body_optional_2:
					// traverse syntax tree node associated with production
					// default-value-expression-body-optional: default-value-expression-body

						m_default_value_expression_body.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_default_value_expression_body?.reparent (this);
		}

		//
		// initialize object associated with syntax rule default-value-expression-body-optional
		//

		public void _init ()
		{
			m_default_value_expression_body = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule default-value-expression-body-optional

		// counter of all nodes associated with syntax rule default-value-expression-body-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule default-value-expression-body-optional
		[DataMember (Name = "m_default_value_expression_body")] public default_value_expression_body m_default_value_expression_body { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule default-value-expression-body-optional

		// delegate function (callback) prototype associated with syntax rule default-value-expression-body-optional
		public delegate bool default_value_expression_body_optional_Callback (SyntaxTreeCallbackReason reason, default_value_expression_body_optional.production_kind kind, default_value_expression_body_optional p_default_value_expression_body_optional);

		// event associated with syntax rule default-value-expression-body-optional
		public event default_value_expression_body_optional_Callback default_value_expression_body_optional_Event;

		// event trigger associated with syntax rule default-value-expression-body-optional
		public bool Raise_default_value_expression_body_optional_Event (SyntaxTreeCallbackReason reason, default_value_expression_body_optional.production_kind kind, default_value_expression_body_optional p_default_value_expression_body_optional)
		{
			bool? status = default_value_expression_body_optional_Event?.Invoke (reason, kind, p_default_value_expression_body_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule default-value-expression-body-optional
		//
		// traverse syntax tree node associated with any production of syntax rule default-value-expression-body-optional
		//

		public void Traverse (default_value_expression_body_optional p_default_value_expression_body_optional)
		{
			if (p_default_value_expression_body_optional.isLocked())
				return;
			p_default_value_expression_body_optional.dolock();
			default_value_expression_body_optional.production_kind kind = (default_value_expression_body_optional.production_kind) p_default_value_expression_body_optional.kind;
			p_default_value_expression_body_optional.turn_reset ();
			if (Raise_default_value_expression_body_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_default_value_expression_body_optional))
			switch (kind)
			{
				case default_value_expression_body_optional.production_kind.g_default_value_expression_body_optional_1:
					// traverse syntax tree node associated with production
					// default-value-expression-body-optional: %empty

				break;
				case default_value_expression_body_optional.production_kind.g_default_value_expression_body_optional_2:
					// traverse syntax tree node associated with production
					// default-value-expression-body-optional: default-value-expression-body

					if (Raise_default_value_expression_body_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_default_value_expression_body_optional))
						Traverse (p_default_value_expression_body_optional.m_default_value_expression_body);
					p_default_value_expression_body_optional.turn_inc ();
					Raise_default_value_expression_body_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_default_value_expression_body_optional);
				break;
			}
			Raise_default_value_expression_body_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_default_value_expression_body_optional);
			p_default_value_expression_body_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule default-value-expression-body-optional
		//

		public void TraverseCommon (default_value_expression_body_optional p_default_value_expression_body_optional)
		{
			default_value_expression_body_optional.production_kind kind = (default_value_expression_body_optional.production_kind) p_default_value_expression_body_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_default_value_expression_body_optional))
			switch (kind)
			{
				case default_value_expression_body_optional.production_kind.g_default_value_expression_body_optional_1:
					// traverse syntax tree node associated with production
					// default-value-expression-body-optional: %empty

				break;
				case default_value_expression_body_optional.production_kind.g_default_value_expression_body_optional_2:
					// traverse syntax tree node associated with production
					// default-value-expression-body-optional: default-value-expression-body

						TraverseCommon (p_default_value_expression_body_optional.m_default_value_expression_body);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_default_value_expression_body_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule default-value-expression-body-optional

		//
		// create syntax tree node associated with production
		// default-value-expression-body-optional: %empty

		//

		public default_value_expression_body_optional default_value_expression_body_optional_1 ()
		{
			default_value_expression_body_optional p_default_value_expression_body_optional_ref = new default_value_expression_body_optional();
			Raise_default_value_expression_body_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, default_value_expression_body_optional.production_kind.g_default_value_expression_body_optional_1, p_default_value_expression_body_optional_ref);
			return p_default_value_expression_body_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// default-value-expression-body-optional: default-value-expression-body

		//

		public default_value_expression_body_optional default_value_expression_body_optional_2 (default_value_expression_body p_default_value_expression_body)
		{
			default_value_expression_body_optional p_default_value_expression_body_optional_ref = new default_value_expression_body_optional(p_default_value_expression_body);
			p_default_value_expression_body.parent = p_default_value_expression_body_optional_ref;
			Raise_default_value_expression_body_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, default_value_expression_body_optional.production_kind.g_default_value_expression_body_optional_2, p_default_value_expression_body_optional_ref);
			return p_default_value_expression_body_optional_ref;
		}
		#endregion
	};
}
