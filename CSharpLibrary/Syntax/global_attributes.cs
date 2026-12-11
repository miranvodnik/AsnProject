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
	// class associated with syntax rule global-attributes
	//

	[DataContract]
	public class	global_attributes : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule global-attributes
		public enum production_kind : ushort	// enumerated production(s) of syntax rule global-attributes
		{
			g_global_attributes_1 = 1,	// global-attribute-sections

		};
		#endregion
		#region production markers associated with the syntax rule global-attributes

		// markers associated with production: global-attributes -> global-attribute-sections

		public enum production_marker_1 : ushort
		{
			m_global_attribute_sections,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule global-attributes

		// Constructor declaration(s) associated with production(s) of syntax rule global-attributes

		//
		// Constructor associated with the following production(s)
		// global-attributes -> global-attribute-sections

		//

		public global_attributes (global_attribute_sections p_global_attribute_sections) : base ((uint) ProductionID._global_attributes_ID, (uint) production_kind.g_global_attributes_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_global_attribute_sections = p_global_attribute_sections;
		}

		public global_attributes () { }

		// Copy constructor

		public global_attributes (global_attributes p_global_attributes) : base (p_global_attributes.id, p_global_attributes.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_global_attributes.appInfo;
			switch ((production_kind) p_global_attributes.kind)
			{
				case production_kind.g_global_attributes_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_global_attribute_sections = (p_global_attributes.m_global_attribute_sections != null) ? new global_attribute_sections (p_global_attributes.m_global_attribute_sections) : null) != null) m_global_attribute_sections.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "global_attributes" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new global_attributes (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_global_attribute_sections?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule global-attributes

		// Content changing function(s) associated with production(s) of syntax rule global-attributes

		//
		// Content changing function associated with following production(s)
		// global-attributes -> global-attribute-sections

		//

		public void change(global_attribute_sections p_global_attribute_sections)
		{
			_init ();
			this.kind = (uint) production_kind.g_global_attributes_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_global_attribute_sections = p_global_attribute_sections;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule global-attributes
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_global_attribute_sections != null) && m_global_attribute_sections.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule global-attributes

		//
		// emit production tree node associated with any production of syntax rule global-attributes
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_global_attributes_1:
					// emit syntax tree node associated with production
					// global-attributes: global-attribute-sections

					s += m_global_attribute_sections.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule global-attributes
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "global_attributes (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_global_attributes_1:
					// emit syntax tree node associated with production
					// global-attributes: global-attribute-sections

					s += m_global_attribute_sections.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule global-attributes

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule global-attributes with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			global_attributes.production_kind kind = (global_attributes.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case global_attributes.production_kind.g_global_attributes_1:
					// traverse syntax tree node associated with production
					// global-attributes: global-attribute-sections

						m_global_attribute_sections.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_global_attribute_sections?.reparent (this);
		}

		//
		// initialize object associated with syntax rule global-attributes
		//

		public void _init ()
		{
			m_global_attribute_sections = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule global-attributes

		// counter of all nodes associated with syntax rule global-attributes
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule global-attributes
		[DataMember (Name = "m_global_attribute_sections")] public global_attribute_sections m_global_attribute_sections { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule global-attributes

		// delegate function (callback) prototype associated with syntax rule global-attributes
		public delegate bool global_attributes_Callback (SyntaxTreeCallbackReason reason, global_attributes.production_kind kind, global_attributes p_global_attributes);

		// event associated with syntax rule global-attributes
		public event global_attributes_Callback global_attributes_Event;

		// event trigger associated with syntax rule global-attributes
		public bool Raise_global_attributes_Event (SyntaxTreeCallbackReason reason, global_attributes.production_kind kind, global_attributes p_global_attributes)
		{
			bool? status = global_attributes_Event?.Invoke (reason, kind, p_global_attributes);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule global-attributes
		//
		// traverse syntax tree node associated with any production of syntax rule global-attributes
		//

		public void Traverse (global_attributes p_global_attributes)
		{
			if (p_global_attributes.isLocked())
				return;
			p_global_attributes.dolock();
			global_attributes.production_kind kind = (global_attributes.production_kind) p_global_attributes.kind;
			p_global_attributes.turn_reset ();
			if (Raise_global_attributes_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_global_attributes))
			switch (kind)
			{
				case global_attributes.production_kind.g_global_attributes_1:
					// traverse syntax tree node associated with production
					// global-attributes: global-attribute-sections

					if (Raise_global_attributes_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_global_attributes))
						Traverse (p_global_attributes.m_global_attribute_sections);
					p_global_attributes.turn_inc ();
					Raise_global_attributes_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_global_attributes);
				break;
			}
			Raise_global_attributes_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_global_attributes);
			p_global_attributes.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule global-attributes
		//

		public void TraverseCommon (global_attributes p_global_attributes)
		{
			global_attributes.production_kind kind = (global_attributes.production_kind) p_global_attributes.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_global_attributes))
			switch (kind)
			{
				case global_attributes.production_kind.g_global_attributes_1:
					// traverse syntax tree node associated with production
					// global-attributes: global-attribute-sections

						TraverseCommon (p_global_attributes.m_global_attribute_sections);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_global_attributes);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule global-attributes

		//
		// create syntax tree node associated with production
		// global-attributes: global-attribute-sections

		//

		public global_attributes global_attributes_1 (global_attribute_sections p_global_attribute_sections)
		{
			global_attributes p_global_attributes_ref = new global_attributes(p_global_attribute_sections);
			p_global_attribute_sections.parent = p_global_attributes_ref;
			Raise_global_attributes_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, global_attributes.production_kind.g_global_attributes_1, p_global_attributes_ref);
			return p_global_attributes_ref;
		}
		#endregion
	};
}
