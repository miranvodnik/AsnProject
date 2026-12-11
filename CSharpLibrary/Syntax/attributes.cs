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
	// class associated with syntax rule attributes
	//

	[DataContract]
	public class	attributes : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule attributes
		public enum production_kind : ushort	// enumerated production(s) of syntax rule attributes
		{
			g_attributes_1 = 1,	// attribute-sections

		};
		#endregion
		#region production markers associated with the syntax rule attributes

		// markers associated with production: attributes -> attribute-sections

		public enum production_marker_1 : ushort
		{
			m_attribute_sections,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule attributes

		// Constructor declaration(s) associated with production(s) of syntax rule attributes

		//
		// Constructor associated with the following production(s)
		// attributes -> attribute-sections

		//

		public attributes (attribute_sections p_attribute_sections) : base ((uint) ProductionID._attributes_ID, (uint) production_kind.g_attributes_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_attribute_sections = p_attribute_sections;
		}

		public attributes () { }

		// Copy constructor

		public attributes (attributes p_attributes) : base (p_attributes.id, p_attributes.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_attributes.appInfo;
			switch ((production_kind) p_attributes.kind)
			{
				case production_kind.g_attributes_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_attribute_sections = (p_attributes.m_attribute_sections != null) ? new attribute_sections (p_attributes.m_attribute_sections) : null) != null) m_attribute_sections.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "attributes" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new attributes (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attribute_sections?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule attributes

		// Content changing function(s) associated with production(s) of syntax rule attributes

		//
		// Content changing function associated with following production(s)
		// attributes -> attribute-sections

		//

		public void change(attribute_sections p_attribute_sections)
		{
			_init ();
			this.kind = (uint) production_kind.g_attributes_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_attribute_sections = p_attribute_sections;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule attributes
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attribute_sections != null) && m_attribute_sections.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule attributes

		//
		// emit production tree node associated with any production of syntax rule attributes
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_attributes_1:
					// emit syntax tree node associated with production
					// attributes: attribute-sections

					s += m_attribute_sections.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule attributes
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "attributes (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_attributes_1:
					// emit syntax tree node associated with production
					// attributes: attribute-sections

					s += m_attribute_sections.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule attributes

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule attributes with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			attributes.production_kind kind = (attributes.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case attributes.production_kind.g_attributes_1:
					// traverse syntax tree node associated with production
					// attributes: attribute-sections

						m_attribute_sections.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_attribute_sections?.reparent (this);
		}

		//
		// initialize object associated with syntax rule attributes
		//

		public void _init ()
		{
			m_attribute_sections = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule attributes

		// counter of all nodes associated with syntax rule attributes
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule attributes
		[DataMember (Name = "m_attribute_sections")] public attribute_sections m_attribute_sections { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule attributes

		// delegate function (callback) prototype associated with syntax rule attributes
		public delegate bool attributes_Callback (SyntaxTreeCallbackReason reason, attributes.production_kind kind, attributes p_attributes);

		// event associated with syntax rule attributes
		public event attributes_Callback attributes_Event;

		// event trigger associated with syntax rule attributes
		public bool Raise_attributes_Event (SyntaxTreeCallbackReason reason, attributes.production_kind kind, attributes p_attributes)
		{
			bool? status = attributes_Event?.Invoke (reason, kind, p_attributes);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule attributes
		//
		// traverse syntax tree node associated with any production of syntax rule attributes
		//

		public void Traverse (attributes p_attributes)
		{
			if (p_attributes.isLocked())
				return;
			p_attributes.dolock();
			attributes.production_kind kind = (attributes.production_kind) p_attributes.kind;
			p_attributes.turn_reset ();
			if (Raise_attributes_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_attributes))
			switch (kind)
			{
				case attributes.production_kind.g_attributes_1:
					// traverse syntax tree node associated with production
					// attributes: attribute-sections

					if (Raise_attributes_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_attributes))
						Traverse (p_attributes.m_attribute_sections);
					p_attributes.turn_inc ();
					Raise_attributes_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_attributes);
				break;
			}
			Raise_attributes_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_attributes);
			p_attributes.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule attributes
		//

		public void TraverseCommon (attributes p_attributes)
		{
			attributes.production_kind kind = (attributes.production_kind) p_attributes.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_attributes))
			switch (kind)
			{
				case attributes.production_kind.g_attributes_1:
					// traverse syntax tree node associated with production
					// attributes: attribute-sections

						TraverseCommon (p_attributes.m_attribute_sections);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_attributes);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule attributes

		//
		// create syntax tree node associated with production
		// attributes: attribute-sections

		//

		public attributes attributes_1 (attribute_sections p_attribute_sections)
		{
			attributes p_attributes_ref = new attributes(p_attribute_sections);
			p_attribute_sections.parent = p_attributes_ref;
			Raise_attributes_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, attributes.production_kind.g_attributes_1, p_attributes_ref);
			return p_attributes_ref;
		}
		#endregion
	};
}
