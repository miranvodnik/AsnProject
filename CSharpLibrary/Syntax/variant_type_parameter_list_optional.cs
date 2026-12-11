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
	// class associated with syntax rule variant-type-parameter-list-optional
	//

	[DataContract]
	public class	variant_type_parameter_list_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule variant-type-parameter-list-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule variant-type-parameter-list-optional
		{
			g_variant_type_parameter_list_optional_1 = 1,	// %empty

			g_variant_type_parameter_list_optional_2 = 2,	// variant-type-parameter-list

		};
		#endregion
		#region production markers associated with the syntax rule variant-type-parameter-list-optional

		// markers associated with production: variant-type-parameter-list-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: variant-type-parameter-list-optional -> variant-type-parameter-list

		public enum production_marker_2 : ushort
		{
			m_variant_type_parameter_list,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule variant-type-parameter-list-optional

		// Constructor declaration(s) associated with production(s) of syntax rule variant-type-parameter-list-optional

		//
		// Constructor associated with the following production(s)
		// variant-type-parameter-list-optional -> %empty

		//

		public variant_type_parameter_list_optional () : base ((uint) ProductionID._variant_type_parameter_list_optional_ID, (uint) production_kind.g_variant_type_parameter_list_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// variant-type-parameter-list-optional -> variant-type-parameter-list

		//

		public variant_type_parameter_list_optional (variant_type_parameter_list p_variant_type_parameter_list) : base ((uint) ProductionID._variant_type_parameter_list_optional_ID, (uint) production_kind.g_variant_type_parameter_list_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_variant_type_parameter_list = p_variant_type_parameter_list;
		}

		// Copy constructor

		public variant_type_parameter_list_optional (variant_type_parameter_list_optional p_variant_type_parameter_list_optional) : base (p_variant_type_parameter_list_optional.id, p_variant_type_parameter_list_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_variant_type_parameter_list_optional.appInfo;
			switch ((production_kind) p_variant_type_parameter_list_optional.kind)
			{
				case production_kind.g_variant_type_parameter_list_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_variant_type_parameter_list_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_variant_type_parameter_list = (p_variant_type_parameter_list_optional.m_variant_type_parameter_list != null) ? new variant_type_parameter_list (p_variant_type_parameter_list_optional.m_variant_type_parameter_list) : null) != null) m_variant_type_parameter_list.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "variant_type_parameter_list_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new variant_type_parameter_list_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_variant_type_parameter_list?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule variant-type-parameter-list-optional

		// Content changing function(s) associated with production(s) of syntax rule variant-type-parameter-list-optional

		//
		// Content changing function associated with following production(s)
		// variant-type-parameter-list-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_variant_type_parameter_list_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// variant-type-parameter-list-optional -> variant-type-parameter-list

		//

		public void change(variant_type_parameter_list p_variant_type_parameter_list)
		{
			_init ();
			this.kind = (uint) production_kind.g_variant_type_parameter_list_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_variant_type_parameter_list = p_variant_type_parameter_list;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule variant-type-parameter-list-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_variant_type_parameter_list != null) && m_variant_type_parameter_list.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule variant-type-parameter-list-optional

		//
		// emit production tree node associated with any production of syntax rule variant-type-parameter-list-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_variant_type_parameter_list_optional_1:
					// emit syntax tree node associated with production
					// variant-type-parameter-list-optional: %empty

				break;
				case production_kind.g_variant_type_parameter_list_optional_2:
					// emit syntax tree node associated with production
					// variant-type-parameter-list-optional: variant-type-parameter-list

					s += m_variant_type_parameter_list.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule variant-type-parameter-list-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "variant_type_parameter_list_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_variant_type_parameter_list_optional_1:
					// emit syntax tree node associated with production
					// variant-type-parameter-list-optional: %empty

				break;
				case production_kind.g_variant_type_parameter_list_optional_2:
					// emit syntax tree node associated with production
					// variant-type-parameter-list-optional: variant-type-parameter-list

					s += m_variant_type_parameter_list.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule variant-type-parameter-list-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule variant-type-parameter-list-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			variant_type_parameter_list_optional.production_kind kind = (variant_type_parameter_list_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case variant_type_parameter_list_optional.production_kind.g_variant_type_parameter_list_optional_1:
					// traverse syntax tree node associated with production
					// variant-type-parameter-list-optional: %empty

				break;
				case variant_type_parameter_list_optional.production_kind.g_variant_type_parameter_list_optional_2:
					// traverse syntax tree node associated with production
					// variant-type-parameter-list-optional: variant-type-parameter-list

						m_variant_type_parameter_list.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_variant_type_parameter_list?.reparent (this);
		}

		//
		// initialize object associated with syntax rule variant-type-parameter-list-optional
		//

		public void _init ()
		{
			m_variant_type_parameter_list = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule variant-type-parameter-list-optional

		// counter of all nodes associated with syntax rule variant-type-parameter-list-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule variant-type-parameter-list-optional
		[DataMember (Name = "m_variant_type_parameter_list")] public variant_type_parameter_list m_variant_type_parameter_list { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule variant-type-parameter-list-optional

		// delegate function (callback) prototype associated with syntax rule variant-type-parameter-list-optional
		public delegate bool variant_type_parameter_list_optional_Callback (SyntaxTreeCallbackReason reason, variant_type_parameter_list_optional.production_kind kind, variant_type_parameter_list_optional p_variant_type_parameter_list_optional);

		// event associated with syntax rule variant-type-parameter-list-optional
		public event variant_type_parameter_list_optional_Callback variant_type_parameter_list_optional_Event;

		// event trigger associated with syntax rule variant-type-parameter-list-optional
		public bool Raise_variant_type_parameter_list_optional_Event (SyntaxTreeCallbackReason reason, variant_type_parameter_list_optional.production_kind kind, variant_type_parameter_list_optional p_variant_type_parameter_list_optional)
		{
			bool? status = variant_type_parameter_list_optional_Event?.Invoke (reason, kind, p_variant_type_parameter_list_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule variant-type-parameter-list-optional
		//
		// traverse syntax tree node associated with any production of syntax rule variant-type-parameter-list-optional
		//

		public void Traverse (variant_type_parameter_list_optional p_variant_type_parameter_list_optional)
		{
			if (p_variant_type_parameter_list_optional.isLocked())
				return;
			p_variant_type_parameter_list_optional.dolock();
			variant_type_parameter_list_optional.production_kind kind = (variant_type_parameter_list_optional.production_kind) p_variant_type_parameter_list_optional.kind;
			p_variant_type_parameter_list_optional.turn_reset ();
			if (Raise_variant_type_parameter_list_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_variant_type_parameter_list_optional))
			switch (kind)
			{
				case variant_type_parameter_list_optional.production_kind.g_variant_type_parameter_list_optional_1:
					// traverse syntax tree node associated with production
					// variant-type-parameter-list-optional: %empty

				break;
				case variant_type_parameter_list_optional.production_kind.g_variant_type_parameter_list_optional_2:
					// traverse syntax tree node associated with production
					// variant-type-parameter-list-optional: variant-type-parameter-list

					if (Raise_variant_type_parameter_list_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_variant_type_parameter_list_optional))
						Traverse (p_variant_type_parameter_list_optional.m_variant_type_parameter_list);
					p_variant_type_parameter_list_optional.turn_inc ();
					Raise_variant_type_parameter_list_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_variant_type_parameter_list_optional);
				break;
			}
			Raise_variant_type_parameter_list_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_variant_type_parameter_list_optional);
			p_variant_type_parameter_list_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule variant-type-parameter-list-optional
		//

		public void TraverseCommon (variant_type_parameter_list_optional p_variant_type_parameter_list_optional)
		{
			variant_type_parameter_list_optional.production_kind kind = (variant_type_parameter_list_optional.production_kind) p_variant_type_parameter_list_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_variant_type_parameter_list_optional))
			switch (kind)
			{
				case variant_type_parameter_list_optional.production_kind.g_variant_type_parameter_list_optional_1:
					// traverse syntax tree node associated with production
					// variant-type-parameter-list-optional: %empty

				break;
				case variant_type_parameter_list_optional.production_kind.g_variant_type_parameter_list_optional_2:
					// traverse syntax tree node associated with production
					// variant-type-parameter-list-optional: variant-type-parameter-list

						TraverseCommon (p_variant_type_parameter_list_optional.m_variant_type_parameter_list);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_variant_type_parameter_list_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule variant-type-parameter-list-optional

		//
		// create syntax tree node associated with production
		// variant-type-parameter-list-optional: %empty

		//

		public variant_type_parameter_list_optional variant_type_parameter_list_optional_1 ()
		{
			variant_type_parameter_list_optional p_variant_type_parameter_list_optional_ref = new variant_type_parameter_list_optional();
			Raise_variant_type_parameter_list_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, variant_type_parameter_list_optional.production_kind.g_variant_type_parameter_list_optional_1, p_variant_type_parameter_list_optional_ref);
			return p_variant_type_parameter_list_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// variant-type-parameter-list-optional: variant-type-parameter-list

		//

		public variant_type_parameter_list_optional variant_type_parameter_list_optional_2 (variant_type_parameter_list p_variant_type_parameter_list)
		{
			variant_type_parameter_list_optional p_variant_type_parameter_list_optional_ref = new variant_type_parameter_list_optional(p_variant_type_parameter_list);
			p_variant_type_parameter_list.parent = p_variant_type_parameter_list_optional_ref;
			Raise_variant_type_parameter_list_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, variant_type_parameter_list_optional.production_kind.g_variant_type_parameter_list_optional_2, p_variant_type_parameter_list_optional_ref);
			return p_variant_type_parameter_list_optional_ref;
		}
		#endregion
	};
}
