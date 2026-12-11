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
	// class associated with syntax rule tuple-element-ref-optional
	//

	[DataContract]
	public class	tuple_element_ref_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule tuple-element-ref-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule tuple-element-ref-optional
		{
			g_tuple_element_ref_optional_1 = 1,	// %empty

			g_tuple_element_ref_optional_2 = 2,	// tuple-element-ref

		};
		#endregion
		#region production markers associated with the syntax rule tuple-element-ref-optional

		// markers associated with production: tuple-element-ref-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: tuple-element-ref-optional -> tuple-element-ref

		public enum production_marker_2 : ushort
		{
			m_tuple_element_ref,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule tuple-element-ref-optional

		// Constructor declaration(s) associated with production(s) of syntax rule tuple-element-ref-optional

		//
		// Constructor associated with the following production(s)
		// tuple-element-ref-optional -> %empty

		//

		public tuple_element_ref_optional () : base ((uint) ProductionID._tuple_element_ref_optional_ID, (uint) production_kind.g_tuple_element_ref_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// tuple-element-ref-optional -> tuple-element-ref

		//

		public tuple_element_ref_optional (tuple_element_ref p_tuple_element_ref) : base ((uint) ProductionID._tuple_element_ref_optional_ID, (uint) production_kind.g_tuple_element_ref_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_tuple_element_ref = p_tuple_element_ref;
		}

		// Copy constructor

		public tuple_element_ref_optional (tuple_element_ref_optional p_tuple_element_ref_optional) : base (p_tuple_element_ref_optional.id, p_tuple_element_ref_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_tuple_element_ref_optional.appInfo;
			switch ((production_kind) p_tuple_element_ref_optional.kind)
			{
				case production_kind.g_tuple_element_ref_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_tuple_element_ref_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_tuple_element_ref = (p_tuple_element_ref_optional.m_tuple_element_ref != null) ? new tuple_element_ref (p_tuple_element_ref_optional.m_tuple_element_ref) : null) != null) m_tuple_element_ref.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "tuple_element_ref_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new tuple_element_ref_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_tuple_element_ref?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule tuple-element-ref-optional

		// Content changing function(s) associated with production(s) of syntax rule tuple-element-ref-optional

		//
		// Content changing function associated with following production(s)
		// tuple-element-ref-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_tuple_element_ref_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// tuple-element-ref-optional -> tuple-element-ref

		//

		public void change(tuple_element_ref p_tuple_element_ref)
		{
			_init ();
			this.kind = (uint) production_kind.g_tuple_element_ref_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_tuple_element_ref = p_tuple_element_ref;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule tuple-element-ref-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_tuple_element_ref != null) && m_tuple_element_ref.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule tuple-element-ref-optional

		//
		// emit production tree node associated with any production of syntax rule tuple-element-ref-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_tuple_element_ref_optional_1:
					// emit syntax tree node associated with production
					// tuple-element-ref-optional: %empty

				break;
				case production_kind.g_tuple_element_ref_optional_2:
					// emit syntax tree node associated with production
					// tuple-element-ref-optional: tuple-element-ref

					s += m_tuple_element_ref.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule tuple-element-ref-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "tuple_element_ref_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_tuple_element_ref_optional_1:
					// emit syntax tree node associated with production
					// tuple-element-ref-optional: %empty

				break;
				case production_kind.g_tuple_element_ref_optional_2:
					// emit syntax tree node associated with production
					// tuple-element-ref-optional: tuple-element-ref

					s += m_tuple_element_ref.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule tuple-element-ref-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule tuple-element-ref-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			tuple_element_ref_optional.production_kind kind = (tuple_element_ref_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case tuple_element_ref_optional.production_kind.g_tuple_element_ref_optional_1:
					// traverse syntax tree node associated with production
					// tuple-element-ref-optional: %empty

				break;
				case tuple_element_ref_optional.production_kind.g_tuple_element_ref_optional_2:
					// traverse syntax tree node associated with production
					// tuple-element-ref-optional: tuple-element-ref

						m_tuple_element_ref.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_tuple_element_ref?.reparent (this);
		}

		//
		// initialize object associated with syntax rule tuple-element-ref-optional
		//

		public void _init ()
		{
			m_tuple_element_ref = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule tuple-element-ref-optional

		// counter of all nodes associated with syntax rule tuple-element-ref-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule tuple-element-ref-optional
		[DataMember (Name = "m_tuple_element_ref")] public tuple_element_ref m_tuple_element_ref { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule tuple-element-ref-optional

		// delegate function (callback) prototype associated with syntax rule tuple-element-ref-optional
		public delegate bool tuple_element_ref_optional_Callback (SyntaxTreeCallbackReason reason, tuple_element_ref_optional.production_kind kind, tuple_element_ref_optional p_tuple_element_ref_optional);

		// event associated with syntax rule tuple-element-ref-optional
		public event tuple_element_ref_optional_Callback tuple_element_ref_optional_Event;

		// event trigger associated with syntax rule tuple-element-ref-optional
		public bool Raise_tuple_element_ref_optional_Event (SyntaxTreeCallbackReason reason, tuple_element_ref_optional.production_kind kind, tuple_element_ref_optional p_tuple_element_ref_optional)
		{
			bool? status = tuple_element_ref_optional_Event?.Invoke (reason, kind, p_tuple_element_ref_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule tuple-element-ref-optional
		//
		// traverse syntax tree node associated with any production of syntax rule tuple-element-ref-optional
		//

		public void Traverse (tuple_element_ref_optional p_tuple_element_ref_optional)
		{
			if (p_tuple_element_ref_optional.isLocked())
				return;
			p_tuple_element_ref_optional.dolock();
			tuple_element_ref_optional.production_kind kind = (tuple_element_ref_optional.production_kind) p_tuple_element_ref_optional.kind;
			p_tuple_element_ref_optional.turn_reset ();
			if (Raise_tuple_element_ref_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_tuple_element_ref_optional))
			switch (kind)
			{
				case tuple_element_ref_optional.production_kind.g_tuple_element_ref_optional_1:
					// traverse syntax tree node associated with production
					// tuple-element-ref-optional: %empty

				break;
				case tuple_element_ref_optional.production_kind.g_tuple_element_ref_optional_2:
					// traverse syntax tree node associated with production
					// tuple-element-ref-optional: tuple-element-ref

					if (Raise_tuple_element_ref_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_tuple_element_ref_optional))
						Traverse (p_tuple_element_ref_optional.m_tuple_element_ref);
					p_tuple_element_ref_optional.turn_inc ();
					Raise_tuple_element_ref_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_tuple_element_ref_optional);
				break;
			}
			Raise_tuple_element_ref_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_tuple_element_ref_optional);
			p_tuple_element_ref_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule tuple-element-ref-optional
		//

		public void TraverseCommon (tuple_element_ref_optional p_tuple_element_ref_optional)
		{
			tuple_element_ref_optional.production_kind kind = (tuple_element_ref_optional.production_kind) p_tuple_element_ref_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_tuple_element_ref_optional))
			switch (kind)
			{
				case tuple_element_ref_optional.production_kind.g_tuple_element_ref_optional_1:
					// traverse syntax tree node associated with production
					// tuple-element-ref-optional: %empty

				break;
				case tuple_element_ref_optional.production_kind.g_tuple_element_ref_optional_2:
					// traverse syntax tree node associated with production
					// tuple-element-ref-optional: tuple-element-ref

						TraverseCommon (p_tuple_element_ref_optional.m_tuple_element_ref);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_tuple_element_ref_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule tuple-element-ref-optional

		//
		// create syntax tree node associated with production
		// tuple-element-ref-optional: %empty

		//

		public tuple_element_ref_optional tuple_element_ref_optional_1 ()
		{
			tuple_element_ref_optional p_tuple_element_ref_optional_ref = new tuple_element_ref_optional();
			Raise_tuple_element_ref_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, tuple_element_ref_optional.production_kind.g_tuple_element_ref_optional_1, p_tuple_element_ref_optional_ref);
			return p_tuple_element_ref_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// tuple-element-ref-optional: tuple-element-ref

		//

		public tuple_element_ref_optional tuple_element_ref_optional_2 (tuple_element_ref p_tuple_element_ref)
		{
			tuple_element_ref_optional p_tuple_element_ref_optional_ref = new tuple_element_ref_optional(p_tuple_element_ref);
			p_tuple_element_ref.parent = p_tuple_element_ref_optional_ref;
			Raise_tuple_element_ref_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, tuple_element_ref_optional.production_kind.g_tuple_element_ref_optional_2, p_tuple_element_ref_optional_ref);
			return p_tuple_element_ref_optional_ref;
		}
		#endregion
	};
}
