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
	// class associated with syntax rule switch-sections-optional
	//

	[DataContract]
	public class	switch_sections_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule switch-sections-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule switch-sections-optional
		{
			g_switch_sections_optional_1 = 1,	// %empty

			g_switch_sections_optional_2 = 2,	// switch-sections

		};
		#endregion
		#region production markers associated with the syntax rule switch-sections-optional

		// markers associated with production: switch-sections-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: switch-sections-optional -> switch-sections

		public enum production_marker_2 : ushort
		{
			m_switch_sections,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule switch-sections-optional

		// Constructor declaration(s) associated with production(s) of syntax rule switch-sections-optional

		//
		// Constructor associated with the following production(s)
		// switch-sections-optional -> %empty

		//

		public switch_sections_optional () : base ((uint) ProductionID._switch_sections_optional_ID, (uint) production_kind.g_switch_sections_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// switch-sections-optional -> switch-sections

		//

		public switch_sections_optional (switch_sections p_switch_sections) : base ((uint) ProductionID._switch_sections_optional_ID, (uint) production_kind.g_switch_sections_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_switch_sections = p_switch_sections;
		}

		// Copy constructor

		public switch_sections_optional (switch_sections_optional p_switch_sections_optional) : base (p_switch_sections_optional.id, p_switch_sections_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_switch_sections_optional.appInfo;
			switch ((production_kind) p_switch_sections_optional.kind)
			{
				case production_kind.g_switch_sections_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_switch_sections_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_switch_sections = (p_switch_sections_optional.m_switch_sections != null) ? new switch_sections (p_switch_sections_optional.m_switch_sections) : null) != null) m_switch_sections.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "switch_sections_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new switch_sections_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_switch_sections?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule switch-sections-optional

		// Content changing function(s) associated with production(s) of syntax rule switch-sections-optional

		//
		// Content changing function associated with following production(s)
		// switch-sections-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_switch_sections_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// switch-sections-optional -> switch-sections

		//

		public void change(switch_sections p_switch_sections)
		{
			_init ();
			this.kind = (uint) production_kind.g_switch_sections_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_switch_sections = p_switch_sections;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule switch-sections-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_switch_sections != null) && m_switch_sections.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule switch-sections-optional

		//
		// emit production tree node associated with any production of syntax rule switch-sections-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_switch_sections_optional_1:
					// emit syntax tree node associated with production
					// switch-sections-optional: %empty

				break;
				case production_kind.g_switch_sections_optional_2:
					// emit syntax tree node associated with production
					// switch-sections-optional: switch-sections

					s += m_switch_sections.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule switch-sections-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "switch_sections_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_switch_sections_optional_1:
					// emit syntax tree node associated with production
					// switch-sections-optional: %empty

				break;
				case production_kind.g_switch_sections_optional_2:
					// emit syntax tree node associated with production
					// switch-sections-optional: switch-sections

					s += m_switch_sections.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule switch-sections-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule switch-sections-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			switch_sections_optional.production_kind kind = (switch_sections_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case switch_sections_optional.production_kind.g_switch_sections_optional_1:
					// traverse syntax tree node associated with production
					// switch-sections-optional: %empty

				break;
				case switch_sections_optional.production_kind.g_switch_sections_optional_2:
					// traverse syntax tree node associated with production
					// switch-sections-optional: switch-sections

						m_switch_sections.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_switch_sections?.reparent (this);
		}

		//
		// initialize object associated with syntax rule switch-sections-optional
		//

		public void _init ()
		{
			m_switch_sections = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule switch-sections-optional

		// counter of all nodes associated with syntax rule switch-sections-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule switch-sections-optional
		[DataMember (Name = "m_switch_sections")] public switch_sections m_switch_sections { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule switch-sections-optional

		// delegate function (callback) prototype associated with syntax rule switch-sections-optional
		public delegate bool switch_sections_optional_Callback (SyntaxTreeCallbackReason reason, switch_sections_optional.production_kind kind, switch_sections_optional p_switch_sections_optional);

		// event associated with syntax rule switch-sections-optional
		public event switch_sections_optional_Callback switch_sections_optional_Event;

		// event trigger associated with syntax rule switch-sections-optional
		public bool Raise_switch_sections_optional_Event (SyntaxTreeCallbackReason reason, switch_sections_optional.production_kind kind, switch_sections_optional p_switch_sections_optional)
		{
			bool? status = switch_sections_optional_Event?.Invoke (reason, kind, p_switch_sections_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule switch-sections-optional
		//
		// traverse syntax tree node associated with any production of syntax rule switch-sections-optional
		//

		public void Traverse (switch_sections_optional p_switch_sections_optional)
		{
			if (p_switch_sections_optional.isLocked())
				return;
			p_switch_sections_optional.dolock();
			switch_sections_optional.production_kind kind = (switch_sections_optional.production_kind) p_switch_sections_optional.kind;
			p_switch_sections_optional.turn_reset ();
			if (Raise_switch_sections_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_switch_sections_optional))
			switch (kind)
			{
				case switch_sections_optional.production_kind.g_switch_sections_optional_1:
					// traverse syntax tree node associated with production
					// switch-sections-optional: %empty

				break;
				case switch_sections_optional.production_kind.g_switch_sections_optional_2:
					// traverse syntax tree node associated with production
					// switch-sections-optional: switch-sections

					if (Raise_switch_sections_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_switch_sections_optional))
						Traverse (p_switch_sections_optional.m_switch_sections);
					p_switch_sections_optional.turn_inc ();
					Raise_switch_sections_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_switch_sections_optional);
				break;
			}
			Raise_switch_sections_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_switch_sections_optional);
			p_switch_sections_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule switch-sections-optional
		//

		public void TraverseCommon (switch_sections_optional p_switch_sections_optional)
		{
			switch_sections_optional.production_kind kind = (switch_sections_optional.production_kind) p_switch_sections_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_switch_sections_optional))
			switch (kind)
			{
				case switch_sections_optional.production_kind.g_switch_sections_optional_1:
					// traverse syntax tree node associated with production
					// switch-sections-optional: %empty

				break;
				case switch_sections_optional.production_kind.g_switch_sections_optional_2:
					// traverse syntax tree node associated with production
					// switch-sections-optional: switch-sections

						TraverseCommon (p_switch_sections_optional.m_switch_sections);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_switch_sections_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule switch-sections-optional

		//
		// create syntax tree node associated with production
		// switch-sections-optional: %empty

		//

		public switch_sections_optional switch_sections_optional_1 ()
		{
			switch_sections_optional p_switch_sections_optional_ref = new switch_sections_optional();
			Raise_switch_sections_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, switch_sections_optional.production_kind.g_switch_sections_optional_1, p_switch_sections_optional_ref);
			return p_switch_sections_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// switch-sections-optional: switch-sections

		//

		public switch_sections_optional switch_sections_optional_2 (switch_sections p_switch_sections)
		{
			switch_sections_optional p_switch_sections_optional_ref = new switch_sections_optional(p_switch_sections);
			p_switch_sections.parent = p_switch_sections_optional_ref;
			Raise_switch_sections_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, switch_sections_optional.production_kind.g_switch_sections_optional_2, p_switch_sections_optional_ref);
			return p_switch_sections_optional_ref;
		}
		#endregion
	};
}
